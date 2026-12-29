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
	/// SkinnedProceduralAnimationExpression, declared in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
	/// </remarks>
	public interface ISkinnedProceduralAnimationExpression
	{
		/// <remarks>
		/// BoneIndices: 'Int32[]' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		IList<int> BoneIndices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneInputNodeHashes: 'Int32[]' in Beyond, Casablanca, Excalibur, FC25, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Excalibur, FC25, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		IList<int> BoneInputNodeHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Graph: 'SkinnedProceduralAnimationExpressionGraph' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		ISkinnedProceduralAnimationExpressionGraph? Graph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RuntimeParameters: 'SPAExpressionRuntimeParameter[]' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		IList<ISPAExpressionRuntimeParameter> RuntimeParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneOutputNodeHashes: 'Int32[]' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		IList<int> BoneOutputNodeHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalsNodeHash: 'Int32' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		int GlobalsNodeHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x09b7102f: '_type_0x6d100c54[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<I_type_0x6d100c54> _field_0x09b7102f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Inputs: 'SPAPortInfo[]' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IList<ISPAPortInfo> Inputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LodPolicy: 'RiggingLodPolicy' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IRiggingLodPolicy? LodPolicy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Outputs: 'SPAPortInfo[]' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IList<ISPAPortInfo> Outputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2027bbf8: '_type_0x9dbd55a6[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<I_type_0x9dbd55a6> _field_0x2027bbf8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
