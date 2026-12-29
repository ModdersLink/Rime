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
	/// BlendGameStateTagAsset, declared in FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IBlendGameStateTagAsset :
		IGameStateTagAsset
	{
		/// <remarks>
		/// GameStateSourceValue: 'ValueAsset' in FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IValueAsset? GameStateSourceValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Spline: 'Float32[]' in FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<float> Spline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
