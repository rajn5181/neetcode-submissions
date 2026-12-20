public class NumMatrix
{
	private int[][] nummatrix = null;
	public NumMatrix(int[][] matrix)
	{
		nummatrix = matrix;
	}

	public int SumRegion(int row1, int col1, int row2, int col2)
	{
		int sm = 0;
		for(int i = row1; i <=row2; i++)
		{
			for(int j= col1; j <=col2; j++)
			{
				sm += nummatrix[i][j];
			}
		}
		return sm;
	}
}

/**
 * Your NumMatrix object will be instantiated and called as such:
 * NumMatrix obj = new NumMatrix(matrix);
 * int param_1 = obj.SumRegion(row1,col1,row2,col2);
 */