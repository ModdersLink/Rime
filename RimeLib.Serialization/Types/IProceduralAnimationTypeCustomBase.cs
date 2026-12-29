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
	/// ProceduralAnimationTypeCustomBase, declared in Excalibur, Incom, Roboto, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Incom, Roboto, Walrus.<br/>
	/// </remarks>
	public interface IProceduralAnimationTypeCustomBase :
		IProceduralAnimationTypeSimple
	{
		/// <remarks>
		/// CustomVertexFragment: 'CustomVertexShader' in Excalibur, Incom, Roboto, Walrus.<br/>
		/// Flags: none in Excalibur, Incom, Roboto, Walrus.<br/>
		/// </remarks>
		ICustomVertexShader? CustomVertexFragment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
