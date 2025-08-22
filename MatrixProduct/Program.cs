using MatrixOperations;
using System.Runtime.CompilerServices;


Double[,] matrixX = new Double[,]
{
    { 1.1, 2.2, 3.3},
    { 4.4, 5.5, 6.6 }
};

Double[,] matrixY = new Double[,]
{
    { 0.5, 1.0, 1.5 },
    { 2.0, 2.5, 3.0 }
};

double[,]? matrixA = new double[,]
        {
            { 1.0, 2.0, 3.0 },
            { 4.0, 5.0, 6.0 }
        };

// Матрица B: 3x2 (3 строки, 2 столбца) - можно перемножить с matrixA
double[,]? matrixB = new double[,]
{
            { 7.0, 8.0 },
            { 9.0, 10.0 },
            { 11.0, 12.0 }
};
Matrix matrixAA = new Matrix(matrixA);
Matrix matrixBB = new Matrix(matrixB);
Matrix? right_answer = new Matrix(new double[,]
{
                { 58.0, 64.0 },
                { 139.0, 154.0 }
});
(matrixAA * matrixBB).PrintMatrix();
Console.WriteLine(" ");
Console.WriteLine((matrixAA * matrixBB).Equals(right_answer));
//(matrixAA * matrixBB).Transpose()?.PrintMatrix();

//Console.WriteLine(" ");
//a.Transpose()?.PrintMatrix();



namespace MatrixOperations
{
    public class Matrix: Object
    {
        Double[,]? matrix;

        public Matrix(Double[,]? Matrix)
        {
            if (Matrix == null)
            {
                matrix = default;
            }
            else { matrix = Matrix; }
        }

        public Double[,]? MatrixValue
        {
            get
            {
                return matrix;
            }

        }



        public void PrintMatrix()
        {
            for (Int32 i = 0; i < this.GetHeight(); i++)
            {
                for (Int32 j = 0; j < this.GetWidth(); j++)
                {
                    Console.Write(this.MatrixValue?[i, j]);
                    Console.Write(" ");
                }
                Console.WriteLine();
            }
        }

        public Int32? GetHeight()
        {
            return MatrixValue?.GetLength(0);
        }

        public Int32? GetWidth()
        {
            return MatrixValue?.GetLength(1);
        }

        public static Matrix? operator +(Matrix? left, Matrix? right)
        {
            Double[,]? sum = default;
            if (((left?.GetHeight().Equals(right?.GetHeight())) is true) &&
                ((left.GetWidth().Equals(right?.GetWidth())) is true))
            {
                if((left.GetHeight().HasValue) && (left.GetWidth().HasValue)){
                    sum = new double[left.GetHeight().GetValueOrDefault(), left.GetWidth().GetValueOrDefault()];
                    for (Int32 i = 0; i < left.GetHeight(); i++)
                    {
                        for (Int32 j = 0; j < right?.GetWidth(); j++)
                        {
                            sum[i, j] = left.MatrixValue[i, j] + right.MatrixValue[i, j];
                        }
                    }
                }
                
            } 
            return new Matrix(sum);
        }

        public static Matrix? operator -(Matrix? left, Matrix? right)
        {
            Double[,]? sum = default;
            if (((left?.GetHeight().Equals(right?.GetHeight())) is true) &&
                ((left.GetWidth().Equals(right?.GetWidth())) is true))
            {
                if ((left.GetHeight().HasValue) && (left.GetWidth().HasValue))
                {
                    sum = new double[left.GetHeight().GetValueOrDefault(), left.GetWidth().GetValueOrDefault()];
                    for (Int32 i = 0; i < left.GetHeight(); i++)
                    {
                        for (Int32 j = 0; j < right?.GetWidth(); j++)
                        {
                            sum[i, j] = left.MatrixValue[i, j] - right.MatrixValue[i, j];
                        }
                    }
                }

            }
            return new Matrix(sum);
        }

        private static Double DotProduct(Double[] a, Double[] b)
        {
            Double answer = default;
            if (a.Length.Equals(b.Length))
            {
                for (Int32 i = 0; i < a.Length; i++)
                {
                    answer += a[i] * b[i];
                }
            }
            return answer;
        }

        private Double[]? GetRow(Int32 row_number)
        {
            Double[]? row = default;
            if (this is not null) {
                row = new Double[this.GetWidth().GetValueOrDefault()];
                for (Int32 i = 0; i < this.GetWidth(); i++)
                {
                    row[i] = MatrixValue[row_number, i]; 
                }
            }
            return row;
        }

        private Double[]? GetColumn(Int32 column_number)
        {
            Double[]? row = default;
            if (this is not null)
            {
                row = new Double[this.GetHeight().GetValueOrDefault()];
                for (Int32 i = 0; i < this.GetHeight(); i++)
                {
                    row[i] = MatrixValue[i, column_number];
                }
            }
            return row;
        }

        public static Matrix? operator *(Matrix? left, Matrix? right)
        {
            Double[,]? product = default;
            if (left?.GetWidth().Equals(right?.GetHeight()) is true)
            {
                product = new double[left.GetHeight().GetValueOrDefault(), right.GetWidth().GetValueOrDefault()];
                for (Int32 i = 0; i < left?.GetHeight(); i++)
                {
                    for(Int32 j = 0;j < right?.GetWidth(); j++)
                    {
                        product[i,j] = DotProduct(left.GetRow(i), right.GetColumn(j));
                    }
                }
            }
            return new Matrix(product);
        }

        public Matrix? Transpose()
        {
            Double[,]? answer = default;
            if (this is not null)
            {
                answer = new double[this.GetWidth().GetValueOrDefault(), this.GetHeight().GetValueOrDefault()];
                for (Int32 i = 0; i < this.GetHeight(); i++)
                {
                    Double[]? row = this.GetRow(i);
                    for (Int32 j = 0; j < this.GetWidth(); j++)
                    {
                        answer[j, i] = row[j];
                    }

                }
            }
            return new Matrix(answer);
        }

        public override bool Equals(object? a)
        {
            if (a is Matrix b)
            {
                if (this == null || b == null) return false;
                if ((this.GetHeight() == b.GetHeight()) && (this.GetWidth() == b.GetWidth()))
                {
                    for (Int32 i = 0; i < b.GetHeight(); i++)
                    {
                        for (Int32 j = 0; j < b?.GetWidth(); j++)
                        {
                            if (this?.MatrixValue?[i, j] - b?.MatrixValue?[i, j] > 0.00001)
                            {
                                return false;
                            }
                        }
                    }
                    return true;
                }
                return false;
            }
            else { return false; }
        }
    }
}



