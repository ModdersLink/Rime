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
	/// SpeakerColorValue, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond.<br/>
	/// </remarks>
	public interface ISpeakerColorValue
	{
		/// <remarks>
		/// WhiteBGColor: 'ColorListValue' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { RawColor: { x: 0.0, y: 0.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" } in Beyond.<br/>
		/// </remarks>
		IColorListValue WhiteBGColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlackBGColor: 'ColorListValue' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" } in Beyond.<br/>
		/// </remarks>
		IColorListValue BlackBGColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
