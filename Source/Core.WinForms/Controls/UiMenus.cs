using Core.Collections;

namespace Core.WinForms.Controls;

public class UiMenus : ToolStripDropDown
{
   protected static StringHash<Specifier> specifiers = [];

   static UiMenus()
   {
      specifiers["background-color"] = new Specifier.ItemColor(SystemColors.Menu);
      specifiers["hover-color"] = new Specifier.ItemColor(SystemColors.MenuHighlight);
      specifiers["text-color"] = new Specifier.ItemColor(SystemColors.MenuText);
      specifiers["disabled-color"] = new Specifier.ItemColor(SystemColors.GrayText);
      specifiers["separator-color"] = new Specifier.ItemColor(SystemColors.ControlDark);
      specifiers["border-color"] = new Specifier.ItemColor(SystemColors.ControlDark);
      specifiers["item-font"] = new Specifier.ItemString("Consolas");
      specifiers["item-font-size"] = new Specifier.ItemFloat(12);
      specifiers["item-height"] = new Specifier.ItemInt(36);
      specifiers["separator-height"] = new Specifier.ItemInt(9);
      specifiers["icon-size"] = new Specifier.ItemInt(18);
      specifiers["icon-padding"] = new Specifier.ItemInt(10);
      specifiers["text-padding"] = new Specifier.ItemInt(32);
      specifiers["text-right-padding"] = new Specifier.ItemInt(16);
      specifiers["min-menu-width"] = new Specifier.ItemInt(120);
      specifiers["max-menu-width"] = new Specifier.ItemInt(800);
   }

   public UiMenus(Action action, params string[] specifiers)
   {
   }
}