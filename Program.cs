using System.Collections;

struct Book
{
  public string masach;
  public string tensach;
  public string tentg;
  public float price;
}
class Program
{
  static Array arbooks;
  static List<Book> lbooks;
  static ArrayList alBooks;
  static T FindBooksByPriceRange<T>(float from, float to)
  {
    if (typeof(T) == typeof(Array))
    {
      Array kq = Array.CreateInstance(typeof(Book),
                                      arbooks.Length);
      int index = 0;
      for (int i = 0; i < arbooks.Length; i++)
      {
        Book loc = (Book)arbooks.GetValue(i);
        if (loc.price >= from && loc.price <= to)
          kq.SetValue(loc, index++);
      }
      return (dynamic)kq;
    }
    else if (typeof(T) == typeof(List<Book>))
    {
      List<Book> kq = new List<Book>();
      for (int i = 0; i < lbooks.Count; i++)
      {
        Book na = lbooks[i];
        if (na.price >= from && na.price <= to)
          kq.Add(na);
      }
      return (dynamic)kq;
    }
    else if (typeof(T) == typeof(ArrayList))
    {
      ArrayList kq = new ArrayList();
      for (int i = 0; i < alBooks.Count; i++)
      {
        Book b = (Book)alBooks[i];
        if (b.price >= from && b.price <= to)
          kq.Add(b);
      }
      return (dynamic)kq;
    }
    else
    {
      return (dynamic)null;
    }
  }
  static void Main(string[] args)
  {
    Console.Clear();

    Book b1 = new Book();
    Book b2 = new Book();
    b1.masach = "B001";
    b1.tensach = "Toán rời rạc";
    b1.tentg = "Nguyễn Văn A";
    b1.price = 25000f;
    b2.masach = "B002";
    b2.tensach = "Lập trình";
    b2.tentg = "Lê Thị B";
    b2.price = 33000f;

    arbooks = Array.CreateInstance(typeof(Book), 5);
    lbooks = new List<Book>();
    alBooks = new ArrayList();

    arbooks.SetValue(b1, 0); arbooks.SetValue(b2, 1);
    lbooks.Add(b1); lbooks.Add(b2);
    alBooks.Add(b1); alBooks.Add(b2);

    FindBooksByPriceRange<Array>(2000f, 40000f);

    FindBooksByPriceRange<List<Book>>(2000f, 40000f);

    FindBooksByPriceRange<ArrayList>(2000f, 40000f);

    //Array ar1 = Array.CreateInstance(typeof(int), 5);
    /*ar1.SetValue( 9, 0);
    ar1.SetValue(19, 1);
    ar1.SetValue(29, 2);
    ar1.SetValue(39, 3);
    ar1.SetValue(49, 4);*/
    /*
    Random rand = new Random();
    for(int i=0; i<ar1.Length; i++)
      ar1.SetValue(rand.Next(0, 10), i);

    //int x = (int)ar1.GetValue(0);
    int sum = 0;
    for(int i=0; i<ar1.Length; i++)
      sum = sum + (int)ar1.GetValue(i);
    
    sum = 0;
    foreach(int v in ar1)
      sum = sum + v;

    //Mảng nhiều chiều tổng quát
    Array ar2 = Array.CreateInstance(
                  typeof(int),
                  new int[]{3, 4},
                  new int[]{0, 1}
                );
    for(int i=ar2.GetLowerBound(0); i<=ar2.GetUpperBound(0); i++)
      for(int j=ar2.GetLowerBound(1); j<=ar2.GetUpperBound(1); j++)
        ar2.SetValue(rand.Next(0, 10), i, j);

    sum = 0;
    for(int i=ar2.GetLowerBound(0); i<=ar2.GetUpperBound(0); i++)
      for(int j=ar2.GetLowerBound(1); j<=ar2.GetUpperBound(1); j++)
        sum = sum + (int)ar2.GetValue(i, j);

    sum = 0;
    foreach(int v in ar2)
      sum = sum + v;
    */
  }
}