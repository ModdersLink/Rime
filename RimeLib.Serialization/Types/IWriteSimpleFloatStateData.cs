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
	/// WriteSimpleFloatStateData, declared in Glacier, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IWriteSimpleFloatStateData :
		IWriteSimpleStateData
	{
		/// <remarks>
		/// Value: 'Float32' in Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston, Walrus.<br/>
		/// Default: 0.0 in Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		float Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
