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
	/// VideoOptionsScreen, declared in Incom, Pamplona, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Pamplona, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IVideoOptionsScreen :
		IDataContainer
	{
		/// <remarks>
		/// Resolutions: 'VideoOptionResolution[]' in Incom, Pamplona, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Pamplona, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<IVideoOptionResolution?> Resolutions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentResolution: 'Int32' in Incom, Pamplona, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Pamplona, Walrus, Whiteshark.<br/>
		/// Default: 0 in Incom, Pamplona, Walrus, Whiteshark.<br/>
		/// </remarks>
		int CurrentResolution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentRefreshRateIndex: 'Int32' in Incom, Pamplona, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Pamplona, Walrus, Whiteshark.<br/>
		/// Default: 0 in Incom, Pamplona, Walrus, Whiteshark.<br/>
		/// </remarks>
		int CurrentRefreshRateIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
