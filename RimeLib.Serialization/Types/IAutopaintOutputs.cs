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
	/// AutopaintOutputs, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IAutopaintOutputs :
		IAsset,
		IAutopaintOutputsBase
	{
		/// <summary>
		/// The type of AutopaintOutputs.Outputs, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IAutopaintOutputBase?&gt;: 'AutopaintOutputBase[]' from Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// IList&lt;IAutopaintOutput?&gt;: 'AutopaintOutput[]' from PVZGW3, Roboto.<br/>
		/// </remarks>
		public union OutputsUnion(IList<IAutopaintOutputBase?>, IList<IAutopaintOutput?>);

		/// <remarks>
		/// Outputs: 'AutopaintOutputBase[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, 'AutopaintOutput[]' in PVZGW3, Roboto.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto.<br/>
		/// </remarks>
		new OutputsUnion Outputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
