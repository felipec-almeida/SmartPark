(() => {
	// ===== DOM ELEMENTS =====
	const baseUrlInput = document.getElementById('baseUrl');
	const connectBtn = document.getElementById('connectBtn');
	const statusEl = document.getElementById('status');
	const parkingLotsEl = document.getElementById('parkingLots');
	const recordsEl = document.getElementById('records');
	const recordsTitle = document.getElementById('recordsTitle');
	const toast = document.getElementById('toast');
	const entryFormWrap = document.getElementById('entryFormWrap');
	const entryForm = document.getElementById('entryForm');
	const cancelEntry = document.getElementById('cancelEntry');
	const createLotBtn = document.getElementById('createLotBtn');
	const submitEntryBtn = document.getElementById('submitEntryBtn');

	// ===== STATE =====
	let baseUrl = baseUrlInput.value || '';
	let currentParkingLotId = null;

	// ===== UI HELPERS =====
	function showToast(msg, ms = 3000) {
		toast.textContent = msg;
		toast.classList.add('show');
		setTimeout(() => toast.classList.remove('show'), ms);
	}

	function setStatus(text) {
		statusEl.textContent = text;
	}

	// ===== API HELPERS =====
	async function apiFetch(path, opts = {}) {
		const url = (baseUrl || '').replace(/\/$/, '') + path;
		try {
			const res = await fetch(url, Object.assign({
				headers: { 'Content-Type': 'application/json' }
			}, opts));
			const txt = await res.text();
			let json = null;
			try {
				json = txt ? JSON.parse(txt) : null;
			} catch (e) {
				json = txt;
			}

			if (!res.ok) {
				if (json && (json.Errors || json.errors)) {
					const errs = json.Errors || json.errors;
					const msg = Array.isArray(errs) ? errs.join(' | ') : String(errs);
					throw new Error(msg);
				}
				const msg = (json && (json.message || json.Message)) || res.statusText || 'Erro na requisição';
				throw new Error(msg);
			}
			return json;
		} catch (err) {
			throw err;
		}
	}

	function extractDataMaybe(payload) {
		if (!payload) return null;
		if (Array.isArray(payload)) return payload;
		return payload.Data || payload.data || payload.Result || payload.result || payload.items || payload;
	}

	function ensureArray(x) {
		if (!x) return [];
		if (Array.isArray(x)) return x;

		// Unwrap common wrappers
		const wrapped = x.Data || x.data || x.Result || x.result || x.items;
		if (wrapped) return ensureArray(wrapped);

		// Check if object looks like an indexed collection (0, 1, 2...)
		if (typeof x === 'object') {
			const keys = Object.keys(x);
			const allNumeric = keys.length > 0 && keys.every(k => String(Number(k)) === k);
			if (allNumeric) {
				return keys.sort((a, b) => Number(a) - Number(b)).map(k => x[k]);
			}
			return [x];
		}

		return [x];
	}

	async function loadParkingLots() {
		setStatus('Carregando vagas...');
		try {
			const payload = await apiFetch('/api/parking-lots/get-list');
			const list = ensureArray(extractDataMaybe(payload));
			renderParkingLots(list);
			setStatus('Vagas carregadas');
		} catch (err) {
			setStatus('Erro ao carregar vagas');
			showToast('Erro: ' + (err.message || err));
		}
	}

	function renderParkingLots(list) {
		parkingLotsEl.innerHTML = '';
		if (!list || list.length === 0) {
			parkingLotsEl.innerHTML = '<div class="card">Nenhuma vaga encontrada.</div>';
			return;
		}
		list.forEach(l => {
			const card = document.createElement('div');
			card.className = 'card';
			const meta = document.createElement('div');
			meta.innerHTML = `<strong>${escapeHtml(l.name || l.Name || '—')}</strong><div class="meta">Total: ${l.totalSpots ?? l.TotalSpots ?? '-'} • Carros: ${l.carSpots ?? l.CarSpots ?? '-'} • Motos: ${l.motorcycleSpots ?? l.MotorcycleSpots ?? '-'}</div>`;
			const actions = document.createElement('div');
			actions.className = 'actions';

			const viewBtn = document.createElement('button');
			viewBtn.textContent = 'Ver Registros';
			viewBtn.onclick = () => { openRecords(l.id || l.Id); };

			const entryBtn = document.createElement('button');
			entryBtn.textContent = 'Registrar Entrada';
			entryBtn.className = 'btn-entry';
			entryBtn.onclick = () => { setEntryBtnActive(entryBtn); openEntryForm(l.id || l.Id); };

			const deleteBtn = document.createElement('button');
			deleteBtn.textContent = 'Excluir Vaga';
			deleteBtn.className = 'btn-danger';
			deleteBtn.onclick = async () => {
				const id = l.id || l.Id;
				if (!id) { showToast('ID da vaga inválido'); return; }
				if (!confirm('Tem certeza que deseja remover esta vaga? Essa ação não pode ser desfeita.')) return;
				try {
					await apiFetch(`/api/parking-lots/${id}`, { method: 'DELETE' });
					showToast('Vaga removida');
					loadParkingLots();
				} catch (err) {
					showToast('Erro ao remover vaga: ' + (err.message || err));
				}
			};

			actions.appendChild(viewBtn);
			actions.appendChild(entryBtn);
			actions.appendChild(deleteBtn);

			card.appendChild(meta);
			card.appendChild(actions);
			parkingLotsEl.appendChild(card);
		});
	}

	async function openRecords(parkingLotId) {
		currentParkingLotId = parkingLotId;
		recordsTitle.textContent = 'Registros — ' + (parkingLotId || '—');
		recordsEl.innerHTML = '<div class="card">Carregando...</div>';
		try {
			const payload = await apiFetch(`/api/parking-records/get-list/${parkingLotId}`);
			const list = ensureArray(extractDataMaybe(payload));
			renderRecords(list);
		} catch (err) {
			recordsEl.innerHTML = '<div class="card">Erro ao carregar registros.</div>';
			showToast('Erro: ' + (err.message || err));
		}
	}

	function renderRecords(list) {
		recordsEl.innerHTML = '';
		if (!list || list.length === 0) {
			recordsEl.innerHTML = '<div class="card">Sem registros.</div>';
			return;
		}
		list.forEach(r => {
			const card = document.createElement('div');
			card.className = 'card';
			const name = r.customer?.name ?? r.Customer?.Name ?? r.customer?.Name ?? '-';
			const plate = r.vehicle?.plate ?? r.Vehicle?.Plate ?? '-';
			const entry = r.entryTime ?? r.EntryTime ?? r.entryTimeUtc ?? '-';
			const exit = r.exitTime ?? r.ExitTime ?? null;
			const vehicleName = r.vehicle?.name ?? r.Vehicle?.Name ?? r.vehicle?.Name ?? '-';
            const vehicleTypeNum = r.vehicle?.type ?? r.Vehicle?.Type ?? 1;
            const vehicleType = vehicleTypeNum === 1 ? 'Carro' : vehicleTypeNum === 2 ? 'Moto' : 'Outro';

			const meta = document.createElement('div');
			meta.innerHTML = `<strong>${escapeHtml(name)}</strong>
                <div class="meta">
                    Veículo ${escapeHtml(vehicleType)}: ${escapeHtml(vehicleName)} • 
                    Placa: ${escapeHtml(plate)} • 
                    Entrada: ${formatDate(entry)} ${exit ? 
                    '• Saída: ' + formatDate(exit) : ''}
                </div>`;

			const actions = document.createElement('div');
			actions.className = 'actions';

			if (!exit) {
				const exitBtn = document.createElement('button');
				exitBtn.textContent = 'Registrar Saída';
				exitBtn.onclick = () => exitRecord(currentParkingLotId, r.id ?? r.Id);
				actions.appendChild(exitBtn);
			}

			card.appendChild(meta);
			card.appendChild(actions);
			recordsEl.appendChild(card);
		});
	}

	function openEntryForm(parkingLotId) {
		document.getElementById('entryParkingLotId').value = parkingLotId;
		entryFormWrap.scrollIntoView({behavior:'smooth'});
	}

	function setEntryBtnActive(btn) {
		// remove previous active
		try {
			const prev = parkingLotsEl.querySelector('.btn-entry.active-entry-btn');
			if (prev && prev !== btn) prev.classList.remove('active-entry-btn');
			if (btn) btn.classList.add('active-entry-btn');
		} catch (e) { /* ignore */ }
	}

	function removeActiveEntryBtn() {
		try {
			const prev = parkingLotsEl.querySelector('.btn-entry.active-entry-btn');
			if (prev) prev.classList.remove('active-entry-btn');
		} catch (e) { /* ignore */ }
	}

	async function exitRecord(parkingLotId, recordId) {
		if (!confirm('Confirmar saída deste veículo?')) return;
		try {
			await apiFetch(`/api/parking-records/${parkingLotId}/${recordId}/exit`, { method: 'PUT' });
			showToast('Saída registrada');
			openRecords(parkingLotId);
		} catch (err) {
			showToast('Erro: ' + (err.message || err));
		}
	}

	entryForm.addEventListener('submit', async (e) => {
		e.preventDefault();
		clearAllFieldErrors();
		const parkingLotId = document.getElementById('entryParkingLotId').value;
		const customerName = document.getElementById('customerName').value.trim();
		const customerCpf = document.getElementById('customerCpf').value.trim();
		const vehicleName = document.getElementById('vehicleName').value.trim();
		let vehiclePlate = document.getElementById('vehiclePlate').value.trim().toUpperCase();
		const vehicleType = Number(document.getElementById('vehicleType').value || 1);
		const requestedHours = Number(document.getElementById('requestedHours').value || 1);

		if (!parkingLotId) { showToast('Selecione uma vaga primeiro'); return; }

		// frontend validations
		let hasError = false;
		if (!customerName) { setFieldError('customerName','O nome do cliente é obrigatório.'); hasError = true; }
		if (!isValidCpf(customerCpf)) { setFieldError('customerCpf','CPF inválido.'); hasError = true; }
		if (!vehicleName) { setFieldError('vehicleName','O nome do veículo é obrigatório.'); hasError = true; }
		// normalize plate
		vehiclePlate = vehiclePlate.replace(/\s+/g,'');
		const plateRe = /^[A-Z]{3}-?[0-9][A-Z0-9][0-9]{2}$/i;
		if (!plateRe.test(vehiclePlate)) { setFieldError('vehiclePlate','Placa inválida. Formato esperado: ABC-1234'); hasError = true; }
		if (!(requestedHours > 0)) { setFieldError('requestedHours','As horas solicitadas devem ser maiores que zero.'); hasError = true; }
		if (hasError) { showToast('Corrija os campos destacados'); return; }

		const body = {
			parkingLotId: parkingLotId,
			customer: { name: customerName, cpf: customerCpf },
			vehicle: { name: vehicleName, plate: vehiclePlate, type: vehicleType },
			entryTime: new Date().toISOString(),
			requestedHours: requestedHours
		};

		// UI: show loading
		submitEntryBtn.disabled = true;
		submitEntryBtn.classList.add('submitting');
		entryFormWrap.classList.add('submitting');
		const spinner = document.createElement('span'); spinner.className = 'spinner'; submitEntryBtn.appendChild(spinner);

		try {
			await apiFetch('/api/parking-records', { method: 'POST', body: JSON.stringify(body) });
			showToast('Entrada registrada');
			entryForm.reset();
			openRecords(parkingLotId);
		} catch (err) {
			// show API validation messages inline when possible
			const msg = err.message || String(err);
			if (msg.includes('|')) {
				const parts = msg.split('|').map(s=>s.trim());
				parts.forEach(p => {
					if (/CPF/i.test(p)) setFieldError('customerCpf', p);
					else if (/placa/i.test(p)) setFieldError('vehiclePlate', p);
					else if (/nome do cliente|cliente/i.test(p)) setFieldError('customerName', p);
					else if (/nome do veículo|veículo/i.test(p)) setFieldError('vehicleName', p);
					else if (/horas/i.test(p)) setFieldError('requestedHours', p);
				});
				showToast(parts.join(' | '));
			} else {
				showToast('Erro: ' + msg);
			}
		} finally {
			// restore UI
			submitEntryBtn.disabled = false;
			submitEntryBtn.classList.remove('submitting');
			entryFormWrap.classList.remove('submitting');
			if (spinner && spinner.parentNode) spinner.parentNode.removeChild(spinner);
				// clear active state from entry button
				removeActiveEntryBtn();
		}
	});

	// clear field errors on input
	['customerName','customerCpf','vehicleName','vehiclePlate','requestedHours'].forEach(id => {
		document.getElementById(id).addEventListener('input', () => clearFieldError(id));
	});

	// CPF mask and validation
	const cpfInput = document.getElementById('customerCpf');
	if (cpfInput) {
		cpfInput.addEventListener('input', (e) => {
			e.target.value = maskCpf(e.target.value);
		});
		cpfInput.addEventListener('paste', (e) => {
			setTimeout(()=>{ e.target.value = maskCpf(e.target.value); }, 0);
		});
	}

    const plateInput = document.getElementById('vehiclePlate');
    if (plateInput) {
        plateInput.addEventListener("input", (e) => {
            e.target.value = maskPlacaCar(e.target.value);
        })
    }

	function maskCpf(v) {
		if (!v) return '';
		const digits = v.replace(/\D/g,'').slice(0,11);
		let out = digits;
		if (digits.length > 9) out = digits.replace(/(\d{3})(\d{3})(\d{3})(\d{2})/, '$1.$2.$3-$4');
		else if (digits.length > 6) out = digits.replace(/(\d{3})(\d{3})(\d+)/, '$1.$2.$3');
		else if (digits.length > 3) out = digits.replace(/(\d{3})(\d+)/, '$1.$2');
		return out;
	}

    function maskPlacaCar(v) {
        if (!v) return '';
        const digits = v.replace(/\W/g,'').slice(0,7).toUpperCase();
        let out = digits;
        if (digits.length > 3) out = digits.replace(/([A-Z]{3})([0-9][A-Z0-9]{0,1})([0-9]{0,2})/, '$1-$2$3');
        return out;
    }

	function isValidCpf(v) {
		if (!v) return false;
		let cpf = v.replace(/\D/g,'');
		if (cpf.length !== 11) return false;
		if ((new Set(cpf.split(''))).size === 1) return false;
		let sum = 0;
		for (let i=0;i<9;i++) sum += (cpf[i]-'0') * (10 - i);
		let rem = (sum * 10) % 11; if (rem === 10 || rem === 11) rem = 0; if (rem !== (cpf[9]-'0')) return false;
		sum = 0;
		for (let i=0;i<10;i++) sum += (cpf[i]-'0') * (11 - i);
		rem = (sum * 10) % 11; if (rem === 10 || rem === 11) rem = 0; return rem === (cpf[10]-'0');
	}

	function setFieldError(fieldId, message) {
		document.getElementById('err-' + fieldId).textContent = message;
		document.getElementById(fieldId).classList.add('input-error');
	}

	function clearFieldError(fieldId) {
		const el = document.getElementById('err-' + fieldId);
		if (el) el.textContent = '';
		const input = document.getElementById(fieldId);
		if (input) input.classList.remove('input-error');
	}

	function clearAllFieldErrors() {
		['customerName','customerCpf','vehicleName','vehiclePlate','requestedHours'].forEach(id => clearFieldError(id));
	}

	cancelEntry.addEventListener('click', () => { entryForm.reset(); removeActiveEntryBtn(); });

		function setConnectBtnState(state, text) {
			// states: idle, connecting, success, error
			connectBtn.classList.remove('connect-btn-default','connect-btn-success','connect-btn-error','connect-btn-disabled');
			switch(state) {
				case 'connecting':
					connectBtn.disabled = true;
					connectBtn.classList.add('connect-btn-disabled');
					connectBtn.textContent = text || 'Conectando...';
					break;
				case 'success':
					connectBtn.disabled = false;
					connectBtn.classList.add('connect-btn-success');
					connectBtn.textContent = text || 'Conectado';
					break;
				case 'error':
					connectBtn.disabled = false;
					connectBtn.classList.add('connect-btn-error');
					connectBtn.textContent = text || 'Erro';
					break;
				default:
					connectBtn.disabled = false;
					connectBtn.classList.add('connect-btn-default');
					connectBtn.textContent = text || 'Conectar';
			}
			// expose state for easier debugging in DevTools
			try { connectBtn.dataset.state = state; } catch(e) { /* ignore in old browsers */ }
		}

		// reset connect state when base URL changes
		baseUrlInput.addEventListener('input', () => {
			setConnectBtnState('idle','Conectar');
		});

		connectBtn.addEventListener('click', () => {
			baseUrl = baseUrlInput.value.trim();
			if (!baseUrl) { showToast('Informe a URL da API'); return; }
			setStatus('Conectando...');
			setConnectBtnState('connecting','Conectando...');
			// quick ping
			apiFetch('/swagger').then(() => { setStatus('Conectado'); setConnectBtnState('success','Conectado'); loadParkingLots(); }).catch((err) => { setStatus('Erro ao conectar'); setConnectBtnState('error','Erro'); showToast('Erro ao conectar: ' + (err.message || err)); });
		});

	// criar vaga de teste via UI
	if (createLotBtn) {
		createLotBtn.addEventListener('click', async () => {
			const sample = {
				name: 'Vaga',
				address: { street: 'Rua UI', number: 1, city: 'Cidade', state: 'SP', zipCode: '00000-000' },
				carSpots: 8,
				motorcycleSpots: 2
			};
			try {
				await apiFetch('/api/parking-lots', { method: 'POST', body: JSON.stringify(sample) });
				showToast('Vaga de teste criada');
				loadParkingLots();
			} catch (err) {
				showToast('Erro ao criar vaga: ' + (err.message || err));
			}
		});
	}

	// initial load
	(function init(){
		baseUrl = baseUrlInput.value.trim();
		// set initial connect button visual state
		if (typeof setConnectBtnState === 'function') setConnectBtnState('idle','Conectar');
		loadParkingLots();
	})();

	// helpers
	function formatDate(v){ if(!v) return '-'; try{ const d=new Date(v); return d.toLocaleString(); }catch(e){ return v; } }
	function escapeHtml(s){ if(!s) return ''; return String(s).replace(/[&<>"'`]/g, c => ({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":"&#39;","`":"&#96;"})[c]); }

})();

