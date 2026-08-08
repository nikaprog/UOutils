// //
// // 12/5/2024
// // by Nika
// //
using System;
namespace FiddlerControls {
  public class Tabs {
    public Tabs() {
    }

    public AnimData controlAnimdata;
    public TileDatas controlTileData;
    public RadarColor controlRadarCol;
    public ItemShowAlternative controlItemShowAlt;
    public LandTilesAlternative controlLandTilesAlt;
    public TextureAlternative controlTextureAlt;

    internal void CrossSelectItem(int index) {

      controlItemShowAlt?.SearchGraphic(index);
      controlTileData?.Select(index, false);
      controlRadarCol?.Select(index, false);
      controlAnimdata?.Select(index);

      Ultima.ItemData item = Ultima.TileData.ItemTable[index];
      FiddlerControls.Gump.Select(item.Animation + 50000);

    }

    internal void CrossSelectLand(int index) {
      controlLandTilesAlt?.SearchGraphic(index);
      controlTileData?.Select(index, true);
      controlRadarCol?.Select(index, true);
      controlTextureAlt?.SearchGraphic(index);

    }
  }
}
