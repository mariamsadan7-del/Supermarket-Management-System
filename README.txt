Smart Market - POS (C# Windows Forms, no database)

HOW TO RUN
1. Install Visual Studio 2022 or later with the ".NET desktop development" workload.
2. Double-click SmartMarket.sln, then press F5.
   (If Visual Studio complains about the target framework, open SmartMarket.csproj and
    change net8.0-windows to the .NET version you have, for example net9.0-windows.)

CUSTOMISE
- Colours            : in UI.cs change  Palette = "Blue";  to "Pink" or "Green", then press F5.
- Data.cs            : categories, products and prices.
- Images\*.png       : product pictures. Replace any file with a real photo using the SAME
                       file name (PNG with transparent background looks best).
- Images\banner.jpg  : the top banner picture.
- MainForm.cs        : TaxRate (14%), store name, colours (Theme in UI.cs).

PRODUCT PHOTOS (replace the placeholder pictures)
- Put your photos in the Images folder (the one next to SmartMarket.csproj, NOT inside bin).
- The file name must be exactly the picture name written at the END of each line in Data.cs,
  for example: milk.png, cheese.png, orange_juice.png, ice_cream.png ...
  (.png, .jpg or .jpeg all work).
- Then press F5 again.
- Tip: for the cleanest look use photos with a white or transparent background.
