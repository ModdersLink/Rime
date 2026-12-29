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
	/// CustomShaderWidgetData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface ICustomShaderWidgetData :
		IUIWidgetEntityData
	{
		/// <summary>
		/// The type of CustomShaderWidgetData.CustomShader, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Genesis.<br/>
		/// ShaderProgram: 'ShaderProgram' from Roboto.<br/>
		/// </remarks>
		public union CustomShaderUnion(int, ShaderProgram);

		/// <remarks>
		/// CustomShader: 'Int32' in Genesis, 'ShaderProgram' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: -1386217832 in Genesis, Roboto.<br/>
		/// </remarks>
		CustomShaderUnion CustomShader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// psParameters0: 'Vec4' in Genesis, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Genesis, Roboto.<br/>
		/// </remarks>
		IVec4 psParameters0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
