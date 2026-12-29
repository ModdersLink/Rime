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
	/// FacialEmotionsConfiguration, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of SystemSettings.Name: "FacialEmotionsConfiguration" in Contact.<br/>
	/// </remarks>
	public interface IFacialEmotionsConfiguration :
		ISystemSettings
	{
		/// <remarks>
		/// FacialEmotionsGlobalAsset: 'FacialEmotionsGlobalAsset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFacialEmotionsGlobalAsset? FacialEmotionsGlobalAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
