///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// ApplyOverridesEntityData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IApplyOverridesEntityData :
		ISaveLoadAppearanceEntityBaseData
	{
		/// <remarks>
		/// ClearSlots: 'AppearanceSlot[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IAppearanceSlot?> ClearSlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Overrides: 'AppearanceOverrideData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IAppearanceOverrideData? Overrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SaveData: 'CustomizationSaveDataDescription' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		new ICustomizationSaveDataDescription? SaveData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
