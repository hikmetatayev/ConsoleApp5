namespace ConsoleApp5
{
    struct Fraction
    {
        public int Numerator;
        public int Denominator;

        public static int GCD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        public Fraction(int numerator, int denominator)
        {
            Numerator = numerator;
            Denominator = denominator;
        }

        public void Simplify()
        {
            int gcd = GCD(Numerator, Denominator);
            Numerator /= gcd;
            Denominator /= gcd;
        }

        public Fraction Sum(Fraction other)
        {
            int numerator = this.Numerator * other.Denominator + other.Numerator * this.Denominator;
            int denominator = this.Denominator * other.Denominator;
            Fraction result = new Fraction(numerator, denominator);
            result.Simplify();
            return result;
        }

        public Fraction Subtract(Fraction other)
        {
            int numerator = this.Numerator * other.Denominator - other.Numerator * this.Denominator;
            int denominator = this.Denominator * other.Denominator;
            Fraction result = new Fraction(numerator, denominator);
            result.Simplify();
            return result;
        }

        public Fraction Multiply(Fraction other)
        {
            int numerator = this.Numerator * other.Numerator;
            int denominator = this.Denominator * other.Denominator;
            return new Fraction(numerator, denominator);
        }

        public Fraction Divide(Fraction other)
        {
            int numerator = this.Numerator * other.Denominator;
            int denominator = this.Denominator * other.Numerator;
            return new Fraction(numerator, denominator);
        }

        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }
    }
     

    internal class Program
    {

        public int[] TwoSum(int[] nums, int target)
        {

            for (int i = 0; i < nums.Length; i++)
            {
                for (int j = i + 1; j < nums.Length; j++)
                {
                    if (nums[i] + nums[j] == target)
                    {
                        return new int[] { i, j };
                    }
                }
            }
            return new int[] { -1, -1 };
        }

        class Counter
        {
            public int min;
            public int max;
            public int current;

            public Counter(int min, int max)
            {
                this.min = min;
                this.max = max;
                this.current = min;
            }

            public void Increment()
            {
                if (current < max)
                {
                    current++;
                }
                else
                {
                    current = min;
                }
            }

            public int GetCurrent()
            {
                return current;
            }
        }

        class Point {

            public int x { get; set; }
            public int y { get; set; }

            public Point()
            {
                x = 0;
                y = 0;
            }

            public Point(int x, int y)
            {
                this.x = x;
                this.y = y;
            }

            public void Show()
            {
                Console.WriteLine($"({x}, {y})");
            }

        }

        static void Main(string[] args)
        {
           


        }
    }
}
