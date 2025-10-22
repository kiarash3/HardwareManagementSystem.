using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

//Code Client  
namespace WhereHouseManagmentSystemApi
{
    
    public delegate void QeueEventHandler<T,U> (T sender, U eventArgs);
    
    public class Program
    {
        static void Main(string[] args)
        {
            QueueEventArgs queueEventArgs = new QueueEventArgs();
        }
    }
    
    
    
    
    public class CustomQueue<T> where T:IEntityPrimeryPropertis, IEntityAddProperty// T = Type
    {
        Queue<T> _queue = null;

        public event QeueEventHandler<CustomQueue<T>, QueueEventArgs> CustomQueueEvent;
        

        public CustomQueue()
        {
            _queue = new Queue<T>();
        }

        public int QueueLength
        {
            get { return _queue.Count; }
        }

        public void AddItem(T item)
        {
            _queue.Enqueue(item);
            QueueEventArgs queueEventArgs = new QueueEventArgs { Message =  $" DateTime:{DateTime.Now.ToString(Constants.DateTimeFormat)} Id:{item.Id}  Name:{item.Name} TypeOf:{item.Type} Qeunity{item.Quantity} has been added to the queue"};
            
            OnQueueChanged(queueEventArgs);
            
        }
        

        public T GeTItem()
        {
            T item = _queue.Dequeue();
            QueueEventArgs queueEventArgs = new QueueEventArgs { Message =  $" DateTime:{DateTime.Now.ToString(Constants.DateTimeFormat)} Id:{item.Id}  Name:{item.Name} TypeOf:{item.Type} Qeunity{item.Quantity} has been proccessed."};
            OnQueueChanged(queueEventArgs);
            return item;

        }

        protected virtual void OnQueueChanged(QueueEventArgs a)
        {
            string message = "";
            CustomQueueEvent?.Invoke(this, new QueueEventArgs { Message = message });
           // CustomQueueEvent(this,a)
        }
        
         public IEnumerator<T>  GetEnumerator()
        {
            return _queue.GetEnumerator();
        }
         
        
    }
    
    public class QueueEventArgs
    {
        public string  Message { get; set; }
    }
    
    
}

