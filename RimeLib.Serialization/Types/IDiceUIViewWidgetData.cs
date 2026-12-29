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
	/// DiceUIViewWidgetData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IDiceUIViewWidgetData :
		IRimeViewWidgetEntityData
	{
		/// <remarks>
		/// ViewModelDataType: 'DiceTypeInfoRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { TypeInfoRef: { TypeInfo: null, Asset: null } } in Glacier.<br/>
		/// </remarks>
		IDiceTypeInfoRef ViewModelDataType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ViewInterfaces: 'DiceUIViewInterfaceRef[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IDiceUIViewInterfaceRef> ViewInterfaces
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
