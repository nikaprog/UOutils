using System;
using System.Collections.Generic;

namespace UOArchitectInterface
{
	[Serializable]
	public class Rect2DCol  
	{
        List<Rect2D> list=new List<Rect2D>();
		public void Add(Rect2D rect)
		{
			list.Add(rect);

		}

		public void Remove(Rect2D rect)
		{
			list.Remove(rect);
		}

		public Rect2D this[int index]
		{
			get{ return list[index]; }	
			set{ list[index] = value; }
		}
        public int Count { get { return list.Count; } }
    }
}
