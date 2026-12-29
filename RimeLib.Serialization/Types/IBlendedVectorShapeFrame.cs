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
	/// BlendedVectorShapeFrame, declared in Beyond, Excalibur, Incom, Kingston, Morrison, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Excalibur, Incom, Kingston, Morrison, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IBlendedVectorShapeFrame
	{
		/// <summary>
		/// The type of BlendedVectorShapeFrame.Shape, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRimeVectorShapeAsset?: 'RimeVectorShapeAsset' from Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// IDiceUIVectorShapeAsset?: 'DiceUIVectorShapeAsset' from Incom, Walrus.<br/>
		/// </remarks>
		public union ShapeUnion(IRimeVectorShapeAsset?, IDiceUIVectorShapeAsset?);

		/// <remarks>
		/// Shape: 'RimeVectorShapeAsset' in Beyond, Excalibur, Kingston, Morrison, Talladega, 'DiceUIVectorShapeAsset' in Incom, Walrus.<br/>
		/// Flags: none in Beyond, Excalibur, Incom, Kingston, Morrison, Talladega, Walrus.<br/>
		/// </remarks>
		ShapeUnion Shape
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceFromPrevious: 'Float32' in Beyond, Excalibur, Incom, Kingston, Morrison, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Incom, Kingston, Morrison, Talladega, Walrus.<br/>
		/// Default: 1.0 in Beyond, Excalibur, Incom, Kingston, Morrison, Talladega, Walrus.<br/>
		/// </remarks>
		float DistanceFromPrevious
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsControlPoint: 'Boolean' in Beyond, Excalibur, Incom, Kingston, Morrison, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Incom, Kingston, Morrison, Talladega, Walrus.<br/>
		/// Default: false in Beyond, Excalibur, Incom, Kingston, Morrison, Talladega, Walrus.<br/>
		/// </remarks>
		bool IsControlPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
