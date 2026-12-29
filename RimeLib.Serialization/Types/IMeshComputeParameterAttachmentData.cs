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
	/// MeshComputeParameterAttachmentData, declared in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IMeshComputeParameterAttachmentData :
		IMeshComputeParameter
	{
		/// <remarks>
		/// AttachementEntryPerLod: 'AttachmentDataEntry' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Default: { Lod5: null, Lod4: null, Lod2: null, Lod0: null, Lod1: null, Lod3: null } in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, { Lod0: null, Lod5: null, Lod4: null, Lod3: null, Lod1: null, Lod2: null } in Glacier, { Lod2: null, Lod5: null, Lod4: null, Lod1: null, Lod3: null, Lod0: null } in Morrison.<br/>
		/// </remarks>
		IAttachmentDataEntry AttachementEntryPerLod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
