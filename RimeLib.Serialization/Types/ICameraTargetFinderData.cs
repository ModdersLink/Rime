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
	/// CameraTargetFinderData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface ICameraTargetFinderData :
		ITargetFinderData
	{
		/// <remarks>
		/// EntityFinders: 'CinebitEntityFinderData[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<ICinebitEntityFinderData?> EntityFinders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// POICategory: 'CinebitSpectatorPOICategory' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 1 in Incom.<br/>
		/// </remarks>
		CinebitSpectatorPOICategory POICategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
