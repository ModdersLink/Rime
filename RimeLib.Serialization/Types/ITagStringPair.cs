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
	/// TagStringPair, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface ITagStringPair
	{
		/// <remarks>
		/// TelemetryString: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "" in Morrison.<br/>
		/// </remarks>
		string TelemetryString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BucketTag: 'EntityTag' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { Hash: 0, ReferenceCount: 0 } in Morrison.<br/>
		/// </remarks>
		IEntityTag BucketTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
