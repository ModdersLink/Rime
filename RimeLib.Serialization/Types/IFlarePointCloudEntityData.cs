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
	/// FlarePointCloudEntityData, declared in Genesis, Glacier, Kingston, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Glacier, Kingston, Roboto.<br/>
	/// </remarks>
	public interface IFlarePointCloudEntityData :
		ISpatialEntityData
	{
		/// <remarks>
		/// Points: 'FlarePoint[]' in Genesis, Glacier, Kingston, Roboto.<br/>
		/// Flags: none in Genesis, Glacier, Kingston, Roboto.<br/>
		/// </remarks>
		IList<IFlarePoint> Points
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
