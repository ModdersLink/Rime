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
	/// VideoOptionResolution, declared in Incom, Pamplona, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Pamplona, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IVideoOptionResolution :
		IDataContainer
	{
		/// <remarks>
		/// RefreshRates: 'VideoOptionResolutionRefreshRate[]' in Incom, Pamplona, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Pamplona, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<IVideoOptionResolutionRefreshRate?> RefreshRates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Width: 'Int32' in Incom, Pamplona, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Pamplona, Walrus, Whiteshark.<br/>
		/// Default: 0 in Incom, Pamplona, Walrus, Whiteshark.<br/>
		/// </remarks>
		int Width
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Height: 'Int32' in Incom, Pamplona, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Pamplona, Walrus, Whiteshark.<br/>
		/// Default: 0 in Incom, Pamplona, Walrus, Whiteshark.<br/>
		/// </remarks>
		int Height
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
