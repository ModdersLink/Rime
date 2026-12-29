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
	/// DebugStringCollectionAsset, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IDebugStringCollectionAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// DebugStrings: 'DebugStringEntry[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IDebugStringEntry> DebugStrings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourceGuid: 'Guid' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Beyond.<br/>
		/// </remarks>
		Guid SourceGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugStringResource: 'ResourceRef' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// </remarks>
		ResourceRef DebugStringResource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
