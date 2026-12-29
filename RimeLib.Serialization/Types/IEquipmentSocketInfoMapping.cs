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
	/// EquipmentSocketInfoMapping, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in DAI.<br/>
	/// </remarks>
	public interface IEquipmentSocketInfoMapping
	{
		/// <remarks>
		/// EquipmentSlot: 'EquipSlot' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		EquipSlot EquipmentSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SocketInfo: 'AppearanceSocketInfo' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IAppearanceSocketInfo? SocketInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
