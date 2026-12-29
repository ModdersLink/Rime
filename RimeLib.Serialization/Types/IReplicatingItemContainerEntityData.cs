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
	/// ReplicatingItemContainerEntityData, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IReplicatingItemContainerEntityData :
		IBaseItemContainerEntityData
	{
		/// <remarks>
		/// StreamManagerNameIdentifier: 'CString' in Excalibur, Roboto.<br/>
		/// Flags: LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: "ReplicatingItemContainer" in Excalibur, Roboto.<br/>
		/// </remarks>
		string StreamManagerNameIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Item: 'ItemWrt' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IItemWrt? Item
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
