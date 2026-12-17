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

/// <summary>UIElementEditBoxEntityData, in Havana, Warsaw.</summary>
public interface IUIElementEditBoxEntityData : IUIElementEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	IUIDataSource DataSource { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint MaxTextLength { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementTrigger> OnEnteredText { get; set; }
	/// <summary>In Warsaw.</summary>
	bool PasswordMaskingEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementEditBoxStyle> Style { get; set; }
}
