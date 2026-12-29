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
	/// DA3PathLink, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IDA3PathLink :
		ICustomPathLinkData
	{
		/// <remarks>
		/// PathLinkType: 'DA3PathLinkType' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1 in DAI.<br/>
		/// </remarks>
		DA3PathLinkType PathLinkType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
