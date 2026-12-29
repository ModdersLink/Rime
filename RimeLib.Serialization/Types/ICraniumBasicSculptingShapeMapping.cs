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
	/// CraniumBasicSculptingShapeMapping, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ICraniumBasicSculptingShapeMapping :
		IAsset
	{
		/// <remarks>
		/// ControlShapes: 'CraniumBasicSculptingShape[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<ICraniumBasicSculptingShape> ControlShapes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
