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
	/// GiveItemEntityData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IGiveItemEntityData :
		IEntityData
	{
		/// <remarks>
		/// Item: 'BaseItemAsset' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBaseItemAsset? Item
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowNotification: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: true in DAI.<br/>
		/// </remarks>
		bool ShowNotification
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
