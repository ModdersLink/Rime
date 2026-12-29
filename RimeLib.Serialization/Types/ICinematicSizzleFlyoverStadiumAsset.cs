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
	/// CinematicSizzleFlyoverStadiumAsset, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface ICinematicSizzleFlyoverStadiumAsset :
		IAsset
	{
		/// <remarks>
		/// FlyoverStadiumData: 'CinematicSizzleFlyoverStadium[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<ICinematicSizzleFlyoverStadium> FlyoverStadiumData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
