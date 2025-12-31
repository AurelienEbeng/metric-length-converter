namespace MidtermFormApp
{
    internal class MetricLength
    {
        private double numForConversion;


        public MetricLength() { }
        public MetricLength(double numForConversion)
        {
            this.numForConversion = numForConversion;
        }
        public double NumForConversion { get; set; }
        public double ConvertFromMetreToYards()
        {
            return NumForConversion * 1.0936;
        }

        public double ConvertFromKilometreToMiles()
        {
            return NumForConversion * 0.6214;
        }

        public double ConvertFromMetreToCentimetre()
        {
            return NumForConversion * 100;
        }

        public double ConvertFromKilometreToMetre()
        {
            return NumForConversion * 1000;
        }
    }
}
