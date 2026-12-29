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
	/// IncomPresContextRegistrarData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IIncomPresContextRegistrarData :
		IEntityData
	{
		/// <remarks>
		/// ContextSpec: 'IncomPresentationContextData' in Incom.<br/>
		/// Flags: Blittable | Homogeneous in Incom.<br/>
		/// Default: { PresContextType: 0, ForceAuthenticPuckScale: false, IsReplay: false, ContinuousUpdate: false } in Incom.<br/>
		/// </remarks>
		IIncomPresentationContextData ContextSpec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
