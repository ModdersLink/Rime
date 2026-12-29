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
	/// SoundSubPatchAsset, declared in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface ISoundSubPatchAsset :
		IAssetWithMetadata
	{
		/// <summary>
		/// The type of SoundSubPatchAsset.RequiredTraits, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ITypeInfoAsset?&gt;: 'TypeInfoAsset[]' from Beyond, Excalibur, Morrison.<br/>
		/// IList&lt;TypeRef&gt;: 'TypeRef[]' from Kingston.<br/>
		/// </remarks>
		public union RequiredTraitsUnion(IList<ITypeInfoAsset?>, IList<TypeRef>);

		/// <remarks>
		/// Patch: 'AudioPatchData' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		IAudioPatchData? Patch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiredTraits: 'TypeInfoAsset[]' in Beyond, Excalibur, Morrison, 'TypeRef[]' in Kingston.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		RequiredTraitsUnion RequiredTraits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SharedData: 'SoundSubPatchSharedData' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		ISoundSubPatchSharedData? SharedData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConfigurationBlock: 'AudioPatchStateConfigurationBlock' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IAudioPatchStateConfigurationBlock? ConfigurationBlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
