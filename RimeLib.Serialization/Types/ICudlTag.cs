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
	/// CudlTag, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Blittable | ValueType in Morrison.<br/>
	/// </remarks>
	public interface ICudlTag
	{
		/// <remarks>
		/// EntityTag: 'EntityTag' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Blittable in Morrison.<br/>
		/// Default: { Name: "", Hash: 0 } in Beyond, { Hash: 0, ReferenceCount: 0 } in Morrison.<br/>
		/// </remarks>
		IEntityTag EntityTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CudlId: 'UInt32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		uint CudlId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
