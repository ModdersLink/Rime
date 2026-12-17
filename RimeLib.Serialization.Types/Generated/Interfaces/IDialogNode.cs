///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>DialogNode, in Havana, Venice, Warsaw.</summary>
public interface IDialogNode : IStateNode
{
	List<IUIPopupButton> Buttons { get; set; }
	string DialogText { get; set; }
	string DialogTitle { get; set; }
}
