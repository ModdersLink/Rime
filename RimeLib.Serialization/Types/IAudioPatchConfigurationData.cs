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
	/// AudioPatchConfigurationData, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IAudioPatchConfigurationData :
		IDataContainer
	{
		/// <remarks>
		/// ConfiguredStateBlockEntries: 'AudioPatchStateEntryConfiguredValue[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IAudioPatchStateEntryConfiguredValue> ConfiguredStateBlockEntries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa5557860: 'AudioPatchTraitConfiguration[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IAudioPatchTraitConfiguration> _field_0xa5557860
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDataId: 'Sha1' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "0000000000000000000000000000000000000000" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		Sha1 DebugDataId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x28ab4a19: 'AudioPatchTraitConfiguration[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IAudioPatchTraitConfiguration> _field_0x28ab4a19
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
