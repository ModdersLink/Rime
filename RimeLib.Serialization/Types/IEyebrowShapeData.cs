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
	/// EyebrowShapeData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface IEyebrowShapeData
	{
		/// <remarks>
		/// Data: 'EyebrowOptionData' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { StringId: "", Tag: "" } in FC25, FC26.<br/>
		/// </remarks>
		IEyebrowOptionData Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShapeType: 'EyebrowShapeType' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		EyebrowShapeType ShapeType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
