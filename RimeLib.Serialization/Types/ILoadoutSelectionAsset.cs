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
	/// LoadoutSelectionAsset, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface ILoadoutSelectionAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// PrimaryItemId: 'ItemDataId' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { Id: 0 } in Excalibur.<br/>
		/// </remarks>
		IItemDataId PrimaryItemId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
