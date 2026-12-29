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
	/// IncludeActionData, declared in Beyond, FC25, FC26, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, FC25, FC26, Madden26.<br/>
	/// </remarks>
	public interface IIncludeActionData :
		IExpressionActionTreeActionData,
		IActionData
	{
		/// <summary>
		/// The type of IncludeActionData.Branch, which differs between games.
		/// </summary>
		/// <remarks>
		/// IEATBranchReference?: 'EATBranchReference' from Beyond.<br/>
		/// IESMBranchReference?: 'ESMBranchReference' from FC25, FC26, Madden26.<br/>
		/// </remarks>
		public union BranchUnion(IEATBranchReference?, IESMBranchReference?);

		/// <remarks>
		/// Branch: 'EATBranchReference' in Beyond, 'ESMBranchReference' in FC25, FC26, Madden26.<br/>
		/// Flags: none in Beyond, FC25, FC26, Madden26.<br/>
		/// </remarks>
		BranchUnion Branch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
