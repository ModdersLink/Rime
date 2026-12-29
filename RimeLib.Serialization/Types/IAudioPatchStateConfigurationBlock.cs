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
	/// AudioPatchStateConfigurationBlock, declared in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IAudioPatchStateConfigurationBlock :
		IDataContainer
	{
		/// <remarks>
		/// ConfiguredStateBlockEntries: 'AudioPatchStateEntryConfiguredValue[]' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<IAudioPatchStateEntryConfiguredValue> ConfiguredStateBlockEntries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReferenceFixupInfos: 'AudioResourceReferenceFixupInfo[]' in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison.<br/>
		/// </remarks>
		IList<IAudioResourceReferenceFixupInfo> ReferenceFixupInfos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDataId: 'Sha1' in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: "0000000000000000000000000000000000000000" in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		Sha1 DebugDataId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartitionGuid: 'Guid' in Beyond, Excalibur, FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Beyond, Excalibur, FC25, Madden25, Morrison.<br/>
		/// </remarks>
		Guid PartitionGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
