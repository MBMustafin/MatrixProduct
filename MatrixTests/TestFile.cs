using MatrixOperations;
using Microsoft.ApplicationInsights;

namespace MatrixTests
{
    [TestClass]
    public sealed class MatrixTests
    {
        [TestMethod]
        public void MatrixProduct1()
        {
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
            Matrix? matrixAA = new Matrix(matrixA);
            Matrix? matrixBB = new Matrix(matrixB);
            Matrix? product = matrixAA * matrixBB;
            Matrix? right_answer = new Matrix(new double[,]
            {
                { 58.0, 64.0 },
                { 139.0, 154.0 }
            });
            Assert.AreEqual(product, right_answer);
        }

    }
}
