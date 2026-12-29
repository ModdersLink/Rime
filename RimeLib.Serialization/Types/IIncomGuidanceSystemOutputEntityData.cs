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
	/// IncomGuidanceSystemOutputEntityData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IIncomGuidanceSystemOutputEntityData :
		IEntityData
	{
		/// <remarks>
		/// FacingReturnPointThreshold: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.7 in Incom.<br/>
		/// </remarks>
		float FacingReturnPointThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerId: 'WSPlayerIdData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IWSPlayerIdData? PlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
