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
	/// UIPlayerGameModeEvent, declared in Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Whiteshark.<br/>
	/// </remarks>
	public interface IUIPlayerGameModeEvent :
		IUIGameEvent
	{
		/// <remarks>
		/// PlayerName: 'CString' in Whiteshark.<br/>
		/// Flags: LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		string PlayerName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerColor: 'Vec3' in Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Whiteshark.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Whiteshark.<br/>
		/// </remarks>
		IVec3 PlayerColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventTextColor: 'Vec3' in Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Whiteshark.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Whiteshark.<br/>
		/// </remarks>
		IVec3 EventTextColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventText: 'CString' in Whiteshark.<br/>
		/// Flags: LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		string EventText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
