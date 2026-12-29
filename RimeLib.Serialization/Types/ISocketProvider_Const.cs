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
	/// SocketProvider_Const, declared in Beyond, Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Morrison.<br/>
	/// </remarks>
	public interface ISocketProvider_Const :
		ISocketProvider
	{
		/// <remarks>
		/// ConstValue: 'SocketId' in Beyond, Contact, Morrison.<br/>
		/// Flags: none in Beyond, Morrison, Blittable in Contact.<br/>
		/// Default: { SelectedSocket: 0 } in Contact, { NameAsset: null, SelectedSocket: 0 } in Morrison.<br/>
		/// </remarks>
		ISocketId ConstValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
