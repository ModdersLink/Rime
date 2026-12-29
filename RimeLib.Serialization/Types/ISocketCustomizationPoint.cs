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
	/// SocketCustomizationPoint, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface ISocketCustomizationPoint :
		IEquipmentCustomizationPointSelectable
	{
		/// <remarks>
		/// PointSocket: 'SocketId' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { NameAsset: null, SelectedSocket: 0 } in Morrison.<br/>
		/// </remarks>
		ISocketId PointSocket
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
