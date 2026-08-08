using System;
using System.Collections.Generic;
using System.Drawing;
using Ultima;

namespace Region_Editor
{
  internal class UndoRect
  {
    private Rectangle rect;

    public UndoRect(Rectangle r)
    {
      this.Rect = r;
    }

    public List<Tile> tiles { get; private set; } = new List<Tile>();
    public Rectangle Rect { get => rect; set => rect = value; }

    internal void Add(Tile t)
    {
      tiles.Add(t);
    }
  }
}