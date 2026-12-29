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
	/// SkinnedProceduralAnimationData, declared in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Casablanca, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus, Class in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
	/// </remarks>
	public interface ISkinnedProceduralAnimationData :
		IAsset
	{
		/// <remarks>
		/// RootPoses: 'SkinnedProceduralAnimationRootPose[]' in Beyond, Casablanca, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		IList<ISkinnedProceduralAnimationRootPose> RootPoses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Bones: 'SkinnedProceduralAnimationBone[]' in Beyond, Casablanca, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		IList<ISkinnedProceduralAnimationBone> Bones
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Expressions: 'SkinnedProceduralAnimationExpression[]' in Beyond, Casablanca, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		IList<ISkinnedProceduralAnimationExpression> Expressions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CullDistance: 'Float32' in Beyond, Casablanca, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Default: 20.0 in Beyond, Casablanca, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		float CullDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CullFadeDistance: 'Float32' in Beyond, Casablanca, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Default: 15.0 in Beyond, Casablanca, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		float CullFadeDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpaType: 'SkinnedProceduralAnimationType' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		SkinnedProceduralAnimationType SpaType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
