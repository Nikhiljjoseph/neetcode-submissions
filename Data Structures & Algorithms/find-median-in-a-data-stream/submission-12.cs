public class MedianFinder {
    int length;
    PriorityQueue<int,int> sstream;
    PriorityQueue<int,int> lstream;

    public MedianFinder() {
        sstream = new PriorityQueue<int,int>();
        lstream = new PriorityQueue<int,int>();
        length = 0;
    }
    
    public void AddNum(int num) {
        length++;
        if(sstream.Count == 0 && lstream.Count == 0)
            sstream.Enqueue(num,-num);
        else{
            if(num > sstream.Peek())    
                lstream.Enqueue(num,num);
            else    
                sstream.Enqueue(num,-num);
        }
        if(Math.Abs(lstream.Count-sstream.Count) > 1){
            if(lstream.Count>sstream.Count){
                int value = lstream.Dequeue();
                sstream.Enqueue(value,-value);
            }
            else{
                int value = sstream.Dequeue();
                lstream.Enqueue(value,value);
            }
        }
    }
    
    public double FindMedian() {
        if(length%2 == 0){
            return (sstream.Peek()+lstream.Peek())/2.0;
        }
        else{
            if(lstream.Count < sstream.Count)
                return (double)sstream.Peek();
            else
                return (double)lstream.Peek();
        }
    }
}
