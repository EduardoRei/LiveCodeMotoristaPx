namespace LiveCode
{
    public class SolicitacaoTransporte
    {
        public string Operation_id { get; set; }
        public string Origin { get; set; }
        public string Destiny { get; set; }
        public int Total_Distance_Km { get; set; }
        public string Cargo_Type { get; set; }
        public double Total_Cargo_Value { get; set; }
        public int Traffic_accident_year_history { get; set; }
        public string Route_Weather_Forecast { get; set; }
        public bool Has_Insurance { get; set; }

    }
}
