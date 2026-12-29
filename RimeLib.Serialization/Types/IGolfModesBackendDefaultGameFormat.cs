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
	/// GolfModesBackendDefaultGameFormat, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfModesBackendDefaultGameFormat :
		ISystemSettings
	{
		/// <remarks>
		/// GameFormatPlayTabEnforcedAssets: 'GolfGameFormatTeamsEnforcedAssets[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IGolfGameFormatTeamsEnforcedAssets> GameFormatPlayTabEnforcedAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameFormat: 'CString' in Talladega.<br/>
		/// Flags: LayoutImmutable in Talladega.<br/>
		/// Default: "" in Talladega.<br/>
		/// </remarks>
		string GameFormat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RestrictionsAsset: 'GolfGameFormatRestrictionsAsset' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IGolfGameFormatRestrictionsAsset? RestrictionsAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameFormatTranslations: 'GolfGameFormatTranslationsPerPathMap' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IGolfGameFormatTranslationsPerPathMap? GameFormatTranslations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
