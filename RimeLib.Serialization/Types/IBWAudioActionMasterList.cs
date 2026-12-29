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
	/// BWAudioActionMasterList, declared in Beyond, Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Morrison.<br/>
	/// </remarks>
	public interface IBWAudioActionMasterList :
		IAsset
	{
		/// <remarks>
		/// Actions: 'BWAudioAction[]' in Beyond, Contact, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		IList<IBWAudioAction?> Actions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MasterPatchAsset: 'SoundPatchAsset' in Beyond, Contact, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		ISoundPatchAsset? MasterPatchAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlotsName: 'CString' in Beyond, Contact, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: "" in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		string SlotsName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
