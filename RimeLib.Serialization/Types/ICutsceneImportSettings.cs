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
	/// CutsceneImportSettings, declared in Casablanca, Contact, DAI, Genesis, Havana, PVZGW2, Pamplona, Tunguska, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Genesis, Havana, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
	/// </remarks>
	public interface ICutsceneImportSettings :
		IAsset
	{
		/// <remarks>
		/// ActorRows: 'DCCActorMappings[]' in Casablanca, Contact, DAI, Genesis, Havana, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Genesis, Havana, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		IList<IDCCActorMappings> ActorRows
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QualityRows: 'DCCQualityToCodecSettings[]' in Casablanca, Contact, DAI, Genesis, Havana, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Genesis, Havana, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		IList<IDCCQualityToCodecSettings> QualityRows
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
