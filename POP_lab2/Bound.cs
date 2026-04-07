class Bound
{
    public Bound(int startIndex, int finishIndex)
    {
        StartIndex = startIndex;
        FinishIndex = finishIndex;
    }

    public int StartIndex { get; set; }
    public int FinishIndex { get; set; }
}public class Main {
     public static void main(String[] args) {
         int dim = 1_000_000_000;
         int threadNum = 12;

         ArrMin arrMin = new ArrMin(dim, threadNum);

         System.out.printf("Масив ініціалізовано. Розмір: %d, Потоків: %d %n",
                 dim, threadNum);

         int[] result = arrMin.threadMin();
         System.out.printf("Мінімальний елемент: %d (індекс: %d)",
                 result[0], result[1]);
     }
 }
