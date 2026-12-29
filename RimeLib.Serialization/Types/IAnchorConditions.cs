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
	/// AnchorConditions, declared in Beyond, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Glacier, Morrison.<br/>
	/// </remarks>
	public interface IAnchorConditions
	{
		/// <remarks>
		/// RequiredMarkupVolumesTags: 'UInt64[]' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IList<ulong> RequiredMarkupVolumesTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiredAnchorTags: 'UInt64[]' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IList<ulong> RequiredAnchorTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludedAnchorTags: 'UInt64[]' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IList<ulong> ExcludedAnchorTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludedMarkupVolumesTags: 'UInt64[]' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IList<ulong> ExcludedMarkupVolumesTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubLevelHash: 'UInt32' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 0 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		uint SubLevelHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SearchType: 'WorldAnchorSearchOutputType' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 0 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		WorldAnchorSearchOutputType SearchType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
