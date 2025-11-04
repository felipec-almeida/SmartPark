namespace SmartPark.Borders.Shared.Messages
{
    public static class ValidationMessages
    {
        public const string NameRequired = "O nome do estacionamento é obrigatório.";
        public const string NameMaxLength = "O nome não pode exceder 100 caracteres.";

        public const string AddressRequired = "O endereço é obrigatório.";
        public const string StreetRequired = "O logradouro é obrigatório.";
        public const string NumberPositive = "O número do endereço deve ser maior que zero.";
        public const string CityRequired = "A cidade é obrigatória.";
        public const string StateRequired = "O estado é obrigatório.";
        public const string ZipCodeRequired = "O CEP é obrigatório.";
        public const string ZipCodeInvalidFormat = "O CEP deve estar no formato 00000-000.";

        public const string CarSpotsNonNegative = "A quantidade de vagas para carros não pode ser negativa.";
        public const string MotorcycleSpotsNonNegative = "A quantidade de vagas para motos não pode ser negativa.";

        public const string ParkingLotIdRequired = "O ID do estacionamento é obrigatório.";
        public const string CustomerRequired = "Os dados do cliente são obrigatórios.";
        public const string VehicleRequired = "Os dados do veículo são obrigatórios.";
        public const string EntryTimeInvalid = "A data/hora de entrada não pode ser futura.";
        public const string RequestedHoursPositive = "As horas solicitadas devem ser maiores que zero.";

        public const string CustomerNameRequired = "O nome do cliente é obrigatório.";
        public const string CustomerCpfInvalid = "O CPF informado é inválido.";

        public const string VehicleNameRequired = "O nome do veículo é obrigatório.";
        public const string VehiclePlateInvalid = "A placa informada é inválida.";
        public const string VehicleTypeInvalid = "O tipo de veículo é inválido.";
    }
}
