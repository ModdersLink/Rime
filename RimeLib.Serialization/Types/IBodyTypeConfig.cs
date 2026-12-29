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
	/// BodyTypeConfig, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// Default of BodyPartBaseConfig.BodyPartIndex: 10 in Incom.<br/>
	/// </remarks>
	public interface IBodyTypeConfig :
		IBodyPartBaseConfig
	{
		/// <remarks>
		/// BodyTypeIndex: 'BodyTypeIndex' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		BodyTypeIndex BodyTypeIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
