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
	/// RaceGenderVoiceEntry, declared in Beyond, Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Morrison.<br/>
	/// </remarks>
	public interface IRaceGenderVoiceEntry :
		IDataContainer
	{
		/// <remarks>
		/// VoiceIds: 'VoiceIdEntry[]' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: none in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		IList<IVoiceIdEntry> VoiceIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gender: 'CharacterGender' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		CharacterGender Gender
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RaceId: 'Int32' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: 0 in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		int RaceId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GenderId: 'Int32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 0 in Contact, DAI.<br/>
		/// </remarks>
		int GenderId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
