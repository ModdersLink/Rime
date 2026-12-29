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
	/// AISoldiersOverride, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Kingston.<br/>
	/// </remarks>
	public interface IAISoldiersOverride
	{
		/// <remarks>
		/// OverrideCategory: 'PackedEnumerationInt' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { Item: null } in Kingston.<br/>
		/// </remarks>
		IPackedEnumerationInt OverrideCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AISoldiers: 'VeniceSoldierCustomizationAsset[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IVeniceSoldierCustomizationAsset?> AISoldiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
